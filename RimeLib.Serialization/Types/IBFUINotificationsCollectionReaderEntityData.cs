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
	/// BFUINotificationsCollectionReaderEntityData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IBFUINotificationsCollectionReaderEntityData :
		IEntityData
	{
		/// <remarks>
		/// _field_0xdf2b766a: 'DiceDataBindingDefinitionAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IDiceDataBindingDefinitionAsset? _field_0xdf2b766a
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// subscriptions: 'NotificationsSubscription[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<INotificationsSubscription> subscriptions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeToLive: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 4.0 in Glacier.<br/>
		/// </remarks>
		float TimeToLive
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReadingState: 'Int32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		int ReadingState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
