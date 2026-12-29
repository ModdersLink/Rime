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
	/// BWCSMAction_SetShaderParameterVariable, declared in Beyond, Contact, DAI, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, DAI, Morrison.<br/>
	/// </remarks>
	public interface IBWCSMAction_SetShaderParameterVariable :
		IBWCSMAction_SetShaderParameter
	{
		/// <remarks>
		/// VariableValues: 'ShaderParamProvider' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: none in Beyond, Contact, DAI, Morrison.<br/>
		/// Default: { W: null, X: null, Y: null, Z: null } in Beyond, { X: null, Y: null, Z: null, W: null } in Contact, DAI, { Y: null, W: null, Z: null, X: null } in Morrison.<br/>
		/// </remarks>
		IShaderParamProvider VariableValues
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
