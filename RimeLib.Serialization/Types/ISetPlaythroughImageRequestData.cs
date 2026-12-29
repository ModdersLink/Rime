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
	/// SetPlaythroughImageRequestData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Contact.<br/>
	/// </remarks>
	public interface ISetPlaythroughImageRequestData
	{
		/// <remarks>
		/// parameters: 'SetPlaythroughImageQueryParameters' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { playthroughId: "", image: "" } in Contact.<br/>
		/// </remarks>
		ISetPlaythroughImageQueryParameters parameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// payload: 'CharStorageImageDto' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		ICharStorageImageDto? payload
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
