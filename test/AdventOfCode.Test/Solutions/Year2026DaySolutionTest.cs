using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;

namespace AdventOfCode.Test.Solutions;

public class Year2026DaySolutionTest : YearTests
{
    public Year2026DaySolutionTest(ITestOutputHelper testOutputHelper) : base(2026, testOutputHelper) {}
    
    [Fact] public Task Day01() => AssertDayAsync("225441216", "62025920");
    [Fact] public Task Day02() => AssertDayAsync("3926", "6259");
    [Fact] public Task Day03() => AssertDayAsync("306", "1254");
    [Fact] public Task Day04() => AssertDayAsync("8005", "1965");
    [Fact] public Task Day05() => AssertDayAsync("26902", "42615836");
    [Fact] public Task Day06() => AssertDayAsync("625", "43,37");
    [Fact] public Task Day07() => AssertDayAsync("17179,18476", "14955,13453");
    [Fact] public Task Day08() => AssertDayAsync("dctjhkfcdrjhdctj", "kfcthjrdkfcchkfc");
    [Fact] public Task Day09() => AssertDayAsync("7968858132", "8735546897");
    [Fact] public Task Day10() => AssertDayAsync("39267072000", "902562360");
    [Fact] public Task Day11() => AssertDayAsync("8664832", "");
}