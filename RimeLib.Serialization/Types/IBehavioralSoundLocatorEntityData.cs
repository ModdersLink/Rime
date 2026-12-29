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
	/// BehavioralSoundLocatorEntityData, declared in Beyond, Excalibur, Morrison, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Excalibur, Morrison, Roboto, Talladega.<br/>
	/// </remarks>
	public interface IBehavioralSoundLocatorEntityData :
		ILocatorEntityData
	{
		/// <remarks>
		/// Behavior: 'BehavioralSoundData' in Beyond, Excalibur, Morrison, Roboto, Talladega.<br/>
		/// Flags: none in Beyond, Excalibur, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		IBehavioralSoundData? Behavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocatorTransforms: 'LocatorTransformData[]' in Beyond, Excalibur, Morrison, Talladega.<br/>
		/// Flags: none in Beyond, Excalibur, Morrison, Talladega.<br/>
		/// </remarks>
		IList<ILocatorTransformData> LocatorTransforms
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsPointCloud: 'Boolean' in Beyond, Excalibur, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Morrison, Talladega.<br/>
		/// Default: false in Beyond, Excalibur, Morrison, Talladega.<br/>
		/// </remarks>
		bool IsPointCloud
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GeneratedEntry: 'Boolean' in Beyond, Excalibur, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Morrison, Roboto, Talladega.<br/>
		/// Default: false in Beyond, Excalibur, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		bool GeneratedEntry
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
