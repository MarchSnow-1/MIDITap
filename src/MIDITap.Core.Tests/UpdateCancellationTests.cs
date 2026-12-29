// 用本地停传响应验证检查取消和下载期限
//
// Verify cancellation and download deadlines with stalled local responses

using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using MIDITap.Core.Update;
using Xunit;

namespace MIDITap.Core.Tests;

public class UpdateCancellationTests
{
    [Fact]
    public async Task CancelledCheckStopsDuringResponse()
    {
        using var server = new MiniHttpServer(_ => (200, null, "{}")) { StallBody = true };
        using var cancellation = new CancellationTokenSource();
        var check = UpdateChecker.ReadLatestReleaseAsync(server.BaseUrl, new UpdateOptions(null), cancellation.Token);
        cancellation.CancelAfter(TimeSpan.FromMilliseconds(250));
        var result = await check.WaitAsync(TimeSpan.FromSeconds(4));
        Assert.Equal(UpdateFailure.Network, result.Failure);
        Assert.True(cancellation.IsCancellationRequested);
    }

    [Fact]
    public async Task StalledBodyTimesOutAndRetainsPreviousFile()
    {
        using var server = new MiniHttpServer(_ => (200, null, "example")) { StallBody = true };
        var directory = Directory.CreateTempSubdirectory();
        var path = Path.Combine(directory.FullName, "example.zip");
        try
        {
            File.WriteAllText(path, "previous");
            var download = UpdateDownloader.DownloadAsync(server.BaseUrl, path, new UpdateOptions(null),
                timeout: TimeSpan.FromSeconds(1));
            Assert.False(await download.WaitAsync(TimeSpan.FromSeconds(5)));
            Assert.Single(server.Requests);
            Assert.False(File.Exists(path + ".part"));
            Assert.Equal("previous", File.ReadAllText(path));
        }
        finally
        {
            directory.Delete(true);
        }
    }
}
