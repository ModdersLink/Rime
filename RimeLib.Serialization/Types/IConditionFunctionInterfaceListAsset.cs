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
	/// ConditionFunctionInterfaceListAsset, declared in Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Roboto.<br/>
	/// </remarks>
	public interface IConditionFunctionInterfaceListAsset :
		IAsset
	{
		/// <remarks>
		/// Assets: 'ConditionFunctionInterfaceAsset[]' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IList<IConditionFunctionInterfaceAsset?> Assets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
