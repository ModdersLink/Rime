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
	/// GetInventoryRequestData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Contact.<br/>
	/// </remarks>
	public interface IGetInventoryRequestData
	{
		/// <remarks>
		/// parameters: 'GetInventoryQueryParameters' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { offset: 0, count: 0, categories: "", Namespace: "default", includeDefinitions: false } in Contact.<br/>
		/// </remarks>
		IGetInventoryQueryParameters parameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
