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
	/// EventSubscriberEntry, declared in PVZGW3, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in PVZGW3, Roboto.<br/>
	/// </remarks>
	public interface IEventSubscriberEntry
	{
		/// <remarks>
		/// Function: 'FunctionTypeInfoRef' in PVZGW3, Roboto.<br/>
		/// Flags: none in PVZGW3, Roboto.<br/>
		/// Default: { Asset: null, TypeInfo: null } in PVZGW3, { TypeInfo: null, Asset: null } in Roboto.<br/>
		/// </remarks>
		IFunctionTypeInfoRef Function
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpdatePass: 'UpdatePassAsset' in PVZGW3, Roboto.<br/>
		/// Flags: none in PVZGW3, Roboto.<br/>
		/// </remarks>
		IUpdatePassAsset? UpdatePass
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
