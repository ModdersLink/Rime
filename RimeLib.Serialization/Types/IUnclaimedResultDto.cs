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
	/// UnclaimedResultDto, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Contact.<br/>
	/// </remarks>
	public interface IUnclaimedResultDto
	{
		/// <remarks>
		/// itemsGranted: 'ItemGrantedResponseDto' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IItemGrantedResponseDto? itemsGranted
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// transaction: 'StoreTransactionDto' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { storeTransactionId: "", articleId: "", storeTransactionState: "", useCount: 0, timestamp: 0 } in Contact.<br/>
		/// </remarks>
		IStoreTransactionDto transaction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
