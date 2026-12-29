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
	/// ExpressionParameterAsset, declared in Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden26.<br/>
	/// </remarks>
	public interface IExpressionParameterAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// ParameterKey: 'ParamDbKeySerialized' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: { Data: "00000000-0000-0000-0000-000000000000" } in Madden26.<br/>
		/// </remarks>
		IParamDbKeySerialized ParameterKey
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
