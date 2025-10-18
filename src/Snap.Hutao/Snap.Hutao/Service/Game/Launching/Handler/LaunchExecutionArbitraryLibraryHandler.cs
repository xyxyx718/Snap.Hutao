// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Core;
using Snap.Hutao.Core.Setting;
using Snap.Hutao.Service.Game.Island;
using Snap.Hutao.Service.Game.Launching.Context;
using Snap.Hutao.Service.Notification;
using System.Collections.Generic;
using System.IO;
using Windows.Storage;

namespace Snap.Hutao.Service.Game.Launching.Handler;

internal sealed class LaunchExecutionArbitraryLibraryHandler : AbstractLaunchExecutionHandler
{
    public override ValueTask ExecuteAsync(LaunchExecutionContext context)
    {
        if (HutaoRuntime.IsProcessElevated && context.LaunchOptions.IsIslandEnabled.Value)
        {
            return Execute(context);
        }

        return ValueTask.CompletedTask;
    }

    private static ValueTask Execute(LaunchExecutionContext context)
    {
        ApplicationDataCompositeValue value = LocalSetting.Get<ApplicationDataCompositeValue>(SettingKeys.LaunchExecutionArbitraryLibrary, []);

        HashSet<string> candidatePaths = new(StringComparer.OrdinalIgnoreCase);

        foreach ((_, object path) in value)
        {
            string pathString = (path as string)?.Trim() ?? string.Empty;
            if (!string.IsNullOrEmpty(pathString))
            {
                candidatePaths.Add(pathString);
            }
        }

        string fallbackListPath = Path.Combine(HutaoRuntime.DataDirectory, "LaunchExecutionArbitraryLibrary.txt");
        if (File.Exists(fallbackListPath))
        {
            foreach (string line in File.ReadLines(fallbackListPath))
            {
                string pathString = line.Trim();

                if (string.IsNullOrEmpty(pathString) || pathString.StartsWith('#') || pathString.StartsWith("//", StringComparison.Ordinal))
                {
                    continue;
                }

                candidatePaths.Add(pathString);
            }
        }

        foreach (string pathString in candidatePaths)
        {
            try
            {
                // File.Exists handles null/empty/whitespace first
                if (File.Exists(pathString) && string.Equals(Path.GetExtension(pathString), ".dll", StringComparison.OrdinalIgnoreCase))
                {
                    DllInjectionUtilities.InjectUsingRemoteThread(pathString, context.Process.Id);
                }
            }
            catch (Exception ex)
            {
                context.Messenger.Send(InfoBarMessage.Error(SH.FormatServiceGameLaunchExecutionArbitraryLibraryInjectionException(pathString), ex));
                context.Process.Kill();
                return ValueTask.FromException(ex);
            }
        }

        context.Process.ResumeMainThread();
        return ValueTask.CompletedTask;
    }
}