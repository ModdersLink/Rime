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
	/// ForcedInductionItemData, declared in Excalibur, Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Roboto.<br/>
	/// </remarks>
	public interface IForcedInductionItemData :
		IPerformanceModificationItemData
	{
		/// <remarks>
		/// Audio: 'ForcedInductionItemAudioData' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Genesis, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { SoundPatchConfigGuid: "00000000-0000-0000-0000-000000000000" } in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		IForcedInductionItemAudioData Audio
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForcedInductionUpgradeIndex: 'UInt32' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Roboto.<br/>
		/// Default: 0 in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		uint ForcedInductionUpgradeIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
