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
	/// ActionFunction_WaitSignal, declared in Beyond, Dingo, Dingo_1.0.32.5, Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5, Glacier.<br/>
	/// </remarks>
	public interface IActionFunction_WaitSignal :
		IAnimationActionFunction,
		IActionFunction
	{
		/// <remarks>
		/// EndAntAsset: 'AntRef' in Beyond, Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Beyond, none in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Beyond, { AssetRef: null } in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		IAntRef EndAntAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WaitForSignalToBeTrue: 'Boolean' in Beyond, Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: true in Beyond, Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		bool WaitForSignalToBeTrue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
