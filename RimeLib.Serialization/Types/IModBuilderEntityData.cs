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
	/// ModBuilderEntityData, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IModBuilderEntityData :
		IEntityData
	{
		/// <summary>
		/// The type of ModBuilderEntityData.OnStartedDelegate, which differs between games.
		/// </summary>
		/// <remarks>
		/// _type_0xaaa96d3b: '_type_0xaaa96d3b' from Glacier.<br/>
		/// _type_0xc4c09b30: '_type_0xc4c09b30' from Kingston.<br/>
		/// </remarks>
		public union OnStartedDelegateUnion(_type_0xaaa96d3b, _type_0xc4c09b30);

		/// <summary>
		/// The type of ModBuilderEntityData.OnStoppedDelegate, which differs between games.
		/// </summary>
		/// <remarks>
		/// _type_0xaaa96d3b: '_type_0xaaa96d3b' from Glacier.<br/>
		/// _type_0xc4c09b30: '_type_0xc4c09b30' from Kingston.<br/>
		/// </remarks>
		public union OnStoppedDelegateUnion(_type_0xaaa96d3b, _type_0xc4c09b30);

		/// <remarks>
		/// OnStartedDelegate: '_type_0xaaa96d3b' in Glacier, '_type_0xc4c09b30' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		OnStartedDelegateUnion OnStartedDelegate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnStoppedDelegate: '_type_0xaaa96d3b' in Glacier, '_type_0xc4c09b30' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		OnStoppedDelegateUnion OnStoppedDelegate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ModBuilderData: 'ModBuilderData' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IModBuilderData? ModBuilderData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Realm: 'Realm' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 2 in Glacier, Kingston.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
