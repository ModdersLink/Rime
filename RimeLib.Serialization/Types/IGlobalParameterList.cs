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
	/// GlobalParameterList, declared in Beyond, Glacier, Kingston, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Glacier, Kingston, Morrison.<br/>
	/// </remarks>
	public interface IGlobalParameterList :
		IAsset
	{
		/// <remarks>
		/// Parameters: 'GlobalParameter[]' in Beyond, Glacier, Kingston, Morrison.<br/>
		/// Flags: none in Beyond, Glacier, Kingston, Morrison.<br/>
		/// </remarks>
		IList<IGlobalParameter> Parameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
