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
	/// AnalogStickStateAsset, declared in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface IAnalogStickStateAsset :
		ITableValueAsset
	{
		/// <remarks>
		/// Default: 'AnalogStickState' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Default: { Current: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, Previous: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, DeltaTicks: 0.0 } in Dingo, FC25, FC26, Madden25, Morrison, { Current: { X: 0.0, Y: 0.0, Z: 0.0, w: 0.0 }, Previous: { X: 0.0, Y: 0.0, Z: 0.0, w: 0.0 }, DeltaTicks: 0.0 } in Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		IAnalogStickState Default
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
