///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// BFSettings, declared in Casablanca, Glacier, Kingston, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Kingston, Tunguska.<br/>
	/// Default of SystemSettings.Name: "BFSettings" in Tunguska.<br/>
	/// </remarks>
	public interface IBFSettings :
		ISystemSettings
	{
		/// <remarks>
		/// LatencyTestInterval: 'Int32' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: 30 in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		int LatencyTestInterval
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SelectableMedalsCount: 'Int32' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: 0 in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		int SelectableMedalsCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeatherSequencerStateOverride: 'Int32' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: -1 in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		int WeatherSequencerStateOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowAIClientBulletDamage: 'Boolean' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: true in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		bool AllowAIClientBulletDamage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HandleAIInput: 'Boolean' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: true in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		bool HandleAIInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisableIgnoreAllUnlocked: 'Boolean' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: false in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		bool DisableIgnoreAllUnlocked
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WatermarkBranchOverride: 'CString' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, LayoutImmutable in Kingston.<br/>
		/// Default: "" in Glacier, Kingston.<br/>
		/// </remarks>
		string WatermarkBranchOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HighTimeNudgeInMS: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 160.0 in Glacier.<br/>
		/// </remarks>
		float HighTimeNudgeInMS
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// QuitHeartbeatTimeout: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 15.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float QuitHeartbeatTimeout
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CriticalTickRateModifier: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.5 in Glacier.<br/>
		/// </remarks>
		float CriticalTickRateModifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CriticalTimeNudgeInMS: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 320.0 in Glacier.<br/>
		/// </remarks>
		float CriticalTimeNudgeInMS
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PublishedStateIndex: 'Int32' in Glacier.<br/>
		/// Flags: Blittable | Homogeneous in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		int PublishedStateIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnsembleHeartbeatIntervalInSeconds: 'Int32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 30 in Glacier.<br/>
		/// </remarks>
		int EnsembleHeartbeatIntervalInSeconds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnsembleHeartbeatEnabled: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool EnsembleHeartbeatEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnablePerfOverlaySimRate: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: true in Glacier.<br/>
		/// </remarks>
		bool EnablePerfOverlaySimRate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// QuitHeartbeat: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: true in Glacier, Kingston.<br/>
		/// </remarks>
		bool QuitHeartbeat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsTechTest: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Glacier, Kingston.<br/>
		/// </remarks>
		bool IsTechTest
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsBFLabs: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool IsBFLabs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceForeground: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool ForceForeground
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PipelineCodeClVerificationEnabled: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: true in Glacier, Kingston.<br/>
		/// </remarks>
		bool PipelineCodeClVerificationEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BrokerAssertContextDataEnabled: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable | Homogeneous in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Glacier, Kingston.<br/>
		/// </remarks>
		bool BrokerAssertContextDataEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableShaderPreload: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool EnableShaderPreload
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsOpenBeta: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Glacier, Kingston.<br/>
		/// </remarks>
		bool IsOpenBeta
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShowWatermarkOnlineStatusText: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Glacier, Kingston.<br/>
		/// </remarks>
		bool ShowWatermarkOnlineStatusText
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PipelineCodeClVerificationRequireAsset: 'Boolean' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Kingston.<br/>
		/// </remarks>
		bool PipelineCodeClVerificationRequireAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShowWatermarkUIStatusText: 'Boolean' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Kingston.<br/>
		/// </remarks>
		bool ShowWatermarkUIStatusText
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProcessAI: 'Boolean' in Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Tunguska.<br/>
		/// Default: true in Tunguska.<br/>
		/// </remarks>
		bool ProcessAI
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
