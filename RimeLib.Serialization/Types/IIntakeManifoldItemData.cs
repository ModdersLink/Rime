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
	/// IntakeManifoldItemData, declared in Genesis.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis.<br/>
	/// </remarks>
	public interface IIntakeManifoldItemData :
		IPerformanceModificationItemData
	{
		/// <remarks>
		/// Audio: 'IntakeManifoldItemAudioData' in Genesis.<br/>
		/// Flags: Blittable in Genesis.<br/>
		/// Default: { IntakeUpgradeIndex: 0 } in Genesis.<br/>
		/// </remarks>
		IIntakeManifoldItemAudioData Audio
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
