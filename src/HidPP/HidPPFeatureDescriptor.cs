using Kwerty.DviZe.Logitech.HidPP.Features.BatteryStatus;
using Kwerty.DviZe.Logitech.HidPP.Features.BatteryStatusV2;
using Kwerty.DviZe.Logitech.HidPP.Features.BatteryVoltage;
using Kwerty.DviZe.Logitech.HidPP.Features.BatteryVoltageV2;
using Kwerty.DviZe.Logitech.HidPP.Features.BrightnessControl;
using Kwerty.DviZe.Logitech.HidPP.Features.ControlList;
using Kwerty.DviZe.Logitech.HidPP.Features.DisableKeys;
using Kwerty.DviZe.Logitech.HidPP.Features.DisableKeysV2;
using Kwerty.DviZe.Logitech.HidPP.Features.DisableKeysV3;
using Kwerty.DviZe.Logitech.HidPP.Features.FeatureSet;
using Kwerty.DviZe.Logitech.HidPP.Features.KeyboardLayout;
using Kwerty.DviZe.Logitech.HidPP.Features.LedControl;
using Kwerty.DviZe.Logitech.HidPP.Features.NameAndType;
using Kwerty.DviZe.Logitech.HidPP.Features.OnboardProfiles;
using Kwerty.DviZe.Logitech.HidPP.Features.OnboardProfilesV2;
using Kwerty.DviZe.Logitech.HidPP.Features.PerKeyLighting;
using Kwerty.DviZe.Logitech.HidPP.Features.PerKeyLightingV2;
using Kwerty.DviZe.Logitech.HidPP.Features.ReceiverNotifications;
using Kwerty.DviZe.Logitech.HidPP.Features.RgbEffects;
using Kwerty.DviZe.Logitech.HidPP.Features.RgbEffectsV2;
using Kwerty.DviZe.Logitech.HidPP.Features.Subdevices;
using Kwerty.DviZe.Logitech.HidPP.Features.UnitAndModel;
using Kwerty.DviZe.Logitech.HidPP.Features.VlpFeatureSet;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Kwerty.DviZe.Logitech.HidPP;

internal abstract class HidPPFeatureDescriptor
{
    public required ushort FeatureId { get; init; }

    public required string FeatureName { get; init; }

    public HidPPProtocol Protocol { get; init; } = HidPPProtocol.Standard;

    public byte MinVersion { get; init; }

    public byte MaxVersion { get; init; } = byte.MaxValue;

    static readonly List<HidPPFeatureDescriptor> descriptors = [];

    static HidPPFeatureDescriptor()
    {
        descriptors.Add(new Descriptor<HidPPFeatureSetFeatureWorker>
        {
            FeatureId = 0x0001,
            FeatureName = "FeatureSet",
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<HidPPUnitAndModelFeatureWorker>
        {
            FeatureId = 0x0003,
            FeatureName = "UnitAndModel",
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<HidPPNameAndTypeFeatureWorker>
        {
            FeatureId = 0x0005,
            FeatureName = "NameAndType",
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<HidPPSubdevicesFeatureWorker>
        {
            FeatureId = 0x0009,
            FeatureName = "Subdevices",
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<HidPPBatteryStatusFeatureWorker>
        {
            FeatureId = 0x1000,
            FeatureName = "BatteryStatus",
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<HidPPBatteryVoltageFeatureWorker>
        {
            FeatureId = 0x1001,
            FeatureName = "BatteryVoltage",
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<HidPPBatteryStatusV2FeatureWorker>
        {
            FeatureId = 0x1004,
            FeatureName = "BatteryStatusV2",
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<HidPPLedControlFeatureWorker>
        {
            FeatureId = 0x1300,
            FeatureName = "LedControl",
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<HidPPReceiverNotificationsFeatureWorker>
        {
            FeatureId = 0x1895,
            FeatureName = "ReceiverNotifications",
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<HidPPControlListFeatureWorker>
        {
            FeatureId = 0x1B10,
            FeatureName = "ControlList",
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<HidPPBatteryVoltageV2FeatureWorker>
        {
            FeatureId = 0x1F20,
            FeatureName = "BatteryVoltageV2",
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<HidPPDisableKeysFeatureWorker>
        {
            FeatureId = 0x4521,
            FeatureName = "DisableKeys",
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<HidPPDisableKeysV2FeatureWorker>
        {
            FeatureId = 0x4522,
            FeatureName = "DisableKeysV2",
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<HidPPDisableKeysV3FeatureWorker>
        {
            FeatureId = 0x4523,
            FeatureName = "DisableKeysV3",
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<HidPPKeyboardLayoutFeatureWorker>
        {
            FeatureId = 0x4540,
            FeatureName = "KeyboardLayout",
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<HidPPBrightnessControlFeatureWorker>
        {
            FeatureId = 0x8040,
            FeatureName = "BrightnessControl",
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<HidPPRgbEffectsFeatureWorker>
        {
            FeatureId = 0x8070,
            FeatureName = "RgbEffects",
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<HidPPRgbEffectsV2FeatureWorker>
        {
            FeatureId = 0x8071,
            FeatureName = "RgbEffectsV2",
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<HidPPPerKeyLightingFeatureWorker>
        {
            FeatureId = 0x8080,
            FeatureName = "PerKeyLighting",
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<HidPPPerKeyLightingV2FeatureWorker>
        {
            FeatureId = 0x8081,
            FeatureName = "PerKeyLightingV2",
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<HidPPOnboardProfilesFeatureWorker>
        {
            FeatureId = 0x8100,
            FeatureName = "OnboardProfiles",
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<HidPPOnboardProfilesV2FeatureWorker>
        {
            FeatureId = 0x8101,
            FeatureName = "OnboardProfilesV2",
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        // VLP features:

        descriptors.Add(new Descriptor<HidPPVlpFeatureSetFeatureWorker>
        {
            FeatureId = 0x0103,
            FeatureName = "VlpFeatureSet",
            Protocol = HidPPProtocol.Vlp,
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });
    }

    public static IReadOnlyList<IHidPPFeatureDescriptor<TFeature>> Resolve<TFeature>() where TFeature : class, IHidPPFeature
    {
        var matches = descriptors.OfType<IHidPPFeatureDescriptor<TFeature>>().ToList();
        return matches.Count > 0 ? matches : throw new NotImplementedException();
    }

    sealed class Descriptor<TFeature> : HidPPFeatureDescriptor, IHidPPFeatureDescriptor<TFeature>
        where TFeature : HidPPFeatureWorker, IHidPPFeature
    {
        public required Func<HidPPFeatureContext, HidPPOptions, ILoggerFactory, TFeature> Factory
        {
            get;
            init
            {
                ArgumentNullException.ThrowIfNull(value, nameof(value));
                field = value;
            }
        }

        public TFeature CreateInstance(HidPPFeatureContext featureContext, HidPPOptions options, ILoggerFactory loggerFactory)
        {
            return Factory.Invoke(featureContext, options, loggerFactory)
                ?? throw new InvalidOperationException("Factory returned null.");
        }
    }
}
