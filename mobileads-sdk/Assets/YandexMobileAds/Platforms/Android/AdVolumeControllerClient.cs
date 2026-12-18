/*
 * This file is a part of the Yandex Advertising Network
 *
 * Version for Unity (C) 2026 YANDEX
 *
 * You may not use this file except in compliance with the License.
 * You may obtain a copy of the License at https://legal.yandex.com/partner_ch/
 */

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using YandexMobileAds.Common;

namespace YandexMobileAds.Platforms.Android
{
    internal sealed class AdVolumeControllerClient : IAdVolumeControllerClient
    {
        private readonly AndroidJavaObject _controller = new AndroidJavaObject(
            "com.yandex.mobile.ads.unity.wrapper.AdVolumeControllerWrapper");

        private readonly HashSet<AdVolumeControllerListener> _pendingListeners =
            new HashSet<AdVolumeControllerListener>();

        public async Task<bool> GetIsMutedAsync()
        {
            return (bool)await CallAsync(listener => _controller.Call("getIsMuted", listener));
        }

        public async Task<float> GetVolumeAsync()
        {
            return (float)await CallAsync(listener => _controller.Call("getVolume", listener));
        }

        public Task SetMutedAsync(bool muted)
        {
            return CallAsync(listener => _controller.Call("setMuted", muted, listener));
        }

        public Task SetVolumeAsync(float volume)
        {
            return CallAsync(listener => _controller.Call("setVolume", volume, listener));
        }

        private async Task<object> CallAsync(Action<AdVolumeControllerListener> invoke)
        {
            var listener = new AdVolumeControllerListener();
            // Unity's Java proxy holds a weak managed reference; retain it until the callback completes.
            lock (_pendingListeners)
            {
                _pendingListeners.Add(listener);
            }
            try
            {
                invoke(listener);
                return await listener.Task;
            }
            finally
            {
                lock (_pendingListeners)
                {
                    _pendingListeners.Remove(listener);
                }
            }
        }

        private sealed class AdVolumeControllerListener : AndroidJavaProxy
        {
            private readonly TaskCompletionSource<object> _completion =
                new TaskCompletionSource<object>(TaskCreationOptions.RunContinuationsAsynchronously);

            public AdVolumeControllerListener() : base(Utils.AdVolumeControllerListenerClassName) { }

            public Task<object> Task { get { return _completion.Task; } }

            [UnityEngine.Scripting.Preserve]
            public void onResult()
            {
                _completion.TrySetResult(null);
            }

            [UnityEngine.Scripting.Preserve]
            public void onMutedResult(bool muted)
            {
                _completion.TrySetResult(muted);
            }

            [UnityEngine.Scripting.Preserve]
            public void onVolumeResult(float volume)
            {
                _completion.TrySetResult(volume);
            }

            [UnityEngine.Scripting.Preserve]
            public void onError(string message)
            {
                _completion.TrySetException(new InvalidOperationException(message));
            }
        }
    }
}
