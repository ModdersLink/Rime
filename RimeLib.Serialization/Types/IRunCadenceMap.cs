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
	/// RunCadenceMap, declared in FC25, FC26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Morrison.<br/>
	/// </remarks>
	public interface IRunCadenceMap :
		IAntAsset
	{
		/// <remarks>
		/// CadenceVsSpeedRaw: 'LinearRunCurve[]' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IList<ILinearRunCurve> CadenceVsSpeedRaw
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CadenceVsSpeed: 'LinearRunCurve[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<ILinearRunCurve> CadenceVsSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
