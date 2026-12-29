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
	/// TimeCurveValueParameter, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Morrison.<br/>
	/// </remarks>
	public interface ITimeCurveValueParameter :
		IDataContainer
	{
		/// <remarks>
		/// TimeCurveParameter: 'AntRef' in Beyond, Morrison.<br/>
		/// Flags: Blittable in Beyond, none in Morrison.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Beyond, { AssetRef: null } in Morrison.<br/>
		/// </remarks>
		IAntRef TimeCurveParameter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeDeltaParameter: 'Float32' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: 0.0 in Beyond, Morrison.<br/>
		/// </remarks>
		float TimeDeltaParameter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
