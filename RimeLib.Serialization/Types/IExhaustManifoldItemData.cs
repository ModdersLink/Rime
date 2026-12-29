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
	/// ExhaustManifoldItemData, declared in Excalibur, Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Roboto.<br/>
	/// Default of PerformanceModificationItemData.ExhaustAudioUpgradeContribution: 0.7 in Excalibur, Roboto.<br/>
	/// </remarks>
	public interface IExhaustManifoldItemData :
		IPerformanceModificationItemData
	{
		/// <remarks>
		/// Audio: 'ExhaustItemAudioData' in Genesis.<br/>
		/// Flags: Blittable in Genesis.<br/>
		/// Default: { ExhaustNoiseIndex: 0, ExhaustToneProfileIndex: 0, OverrunUpgradeIndex: 0 } in Genesis.<br/>
		/// </remarks>
		IExhaustItemAudioData Audio
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
