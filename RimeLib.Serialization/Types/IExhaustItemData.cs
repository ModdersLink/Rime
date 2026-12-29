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
	/// ExhaustItemData, declared in Excalibur, Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Roboto.<br/>
	/// </remarks>
	public interface IExhaustItemData :
		IVisualCustomizationItemData,
		ICustomizationItemData
	{
		/// <remarks>
		/// Audio: 'ExhaustItemAudioData' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Genesis, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { ExhaustTipLength: 0, ExhaustTipGirth: 0 } in Excalibur, { ExhaustNoiseIndex: 0, ExhaustToneProfileIndex: 0, OverrunUpgradeIndex: 0 } in Genesis, { ExhaustTipGirth: 0, ExhaustTipLength: 0 } in Roboto.<br/>
		/// </remarks>
		IExhaustItemAudioData Audio
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EffectSetId: 'UInt32' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: 0 in Genesis.<br/>
		/// </remarks>
		uint EffectSetId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
