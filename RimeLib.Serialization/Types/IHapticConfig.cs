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
	/// HapticConfig, declared in Madden25, Madden26, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26, Talladega.<br/>
	/// </remarks>
	public interface IHapticConfig :
		IDataContainer,
		IAsset
	{
		/// <remarks>
		/// WaveName: 'CString' in Madden25, Madden26.<br/>
		/// Flags: LayoutImmutable in Madden25, none in Madden26.<br/>
		/// Default: "" in Madden25, Madden26.<br/>
		/// </remarks>
		string WaveName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RumbleDuration: 'HapticRumbleDuration' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 3 in Madden25, Madden26.<br/>
		/// </remarks>
		HapticRumbleDuration RumbleDuration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Name: 'HapticName' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0 in Madden25, Madden26.<br/>
		/// </remarks>
		new HapticName Name
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RumbleStrength: 'HapticRumbleStrength' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 2 in Madden25, 3 in Madden26.<br/>
		/// </remarks>
		HapticRumbleStrength RumbleStrength
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RumbleBody: 'HapticRumbleBody' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 3 in Madden25, Madden26.<br/>
		/// </remarks>
		HapticRumbleBody RumbleBody
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Priority: 'HapticPriority' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 3 in Madden25, 0 in Madden26.<br/>
		/// </remarks>
		HapticPriority Priority
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RumbleTrigger: 'HapticRumbleTrigger' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0 in Madden25, Madden26.<br/>
		/// </remarks>
		HapticRumbleTrigger RumbleTrigger
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VibrationData: 'HapticVibrationData' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// Default: { WaveAsset: null, RumbleDuration: 3, RumbleStrength: 2, RumbleTrigger: 0, ClubType: 0, RumbleBody: 3 } in Talladega.<br/>
		/// </remarks>
		IHapticVibrationData VibrationData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HapticNameToTrigger: 'HapticName' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0 in Talladega.<br/>
		/// </remarks>
		HapticName HapticNameToTrigger
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
