using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;

namespace CastVisitorTest;

[MemoryDiagnoser]
[Orderer(SummaryOrderPolicy.FastestToSlowest)]
[RankColumn]
public class CastVsVisitorBenchmark
{
    private Shape[] _shapes = null!;
    private MoveVisitor _visitor = null!;

    [Params(100, 1000, 10000)]
    public int ShapeCount { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _shapes = new Shape[ShapeCount];
        var random = new Random(42);

        for (int i = 0; i < ShapeCount; i++)
        {
            var shapeType = i % 3;
            _shapes[i] = shapeType switch
            {
                0 => new Circle(random.NextDouble() * 100, random.NextDouble() * 1000, random.NextDouble() * 1000),
                1 => new Rectangle(random.NextDouble() * 100, random.NextDouble() * 100, random.NextDouble() * 1000, random.NextDouble() * 1000),
                _ => new Logic($"State{i}")
            };
        }

        _visitor = new MoveVisitor(10, 10);
    }

    [Benchmark(Baseline = true)]
    public void MoveByCast()
    {
        _shapes.OfType<IMovable>().ToList().ForEach(shape => shape.Move(10, 10));
    }

    [Benchmark]
    public void MoveByVisitor()
    {
        foreach (var shape in _shapes)
        {
            shape.Accept(_visitor);
        }
    }
}
