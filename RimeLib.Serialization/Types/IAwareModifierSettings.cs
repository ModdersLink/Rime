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
	/// AwareModifierSettings, declared in Incom, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Walrus.<br/>
	/// </remarks>
	public interface IAwareModifierSettings :
		IDataContainer
	{
		/// <remarks>
		/// Curve: 'PiecewiseLinearCurve' in Incom, Walrus.<br/>
		/// Flags: none in Incom, Walrus.<br/>
		/// Default: { Points: null, InterpolateCurve: true } in Incom, Walrus.<br/>
		/// </remarks>
		IPiecewiseLinearCurve Curve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
