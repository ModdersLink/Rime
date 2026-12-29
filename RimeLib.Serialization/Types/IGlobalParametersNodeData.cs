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
	/// GlobalParametersNodeData, declared in Beyond, Glacier, Kingston, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Glacier, Kingston, Morrison.<br/>
	/// </remarks>
	public interface IGlobalParametersNodeData :
		IAudioGraphNodeData
	{
		/// <remarks>
		/// ParameterList: 'GlobalParameterList' in Beyond, Glacier, Kingston, Morrison.<br/>
		/// Flags: none in Beyond, Glacier, Kingston, Morrison.<br/>
		/// </remarks>
		IGlobalParameterList? ParameterList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ParameterGroups: 'ParameterGroup[]' in Beyond, Glacier, Kingston, Morrison.<br/>
		/// Flags: none in Beyond, Glacier, Kingston, Morrison.<br/>
		/// </remarks>
		IList<IParameterGroup?> ParameterGroups
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
