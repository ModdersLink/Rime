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
	/// TrackedAction_CustomizationCarPartPerformanceChanged, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// </remarks>
	public interface ITrackedAction_CustomizationCarPartPerformanceChanged :
		ITrackedAction
	{
		/// <remarks>
		/// CarParts: 'CarPerformanceCustomization[]' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IList<CarPerformanceCustomization> CarParts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetNum: 'UInt32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 1 in Excalibur.<br/>
		/// </remarks>
		uint TargetNum
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
