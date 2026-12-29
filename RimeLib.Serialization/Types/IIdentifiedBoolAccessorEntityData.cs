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
	/// IdentifiedBoolAccessorEntityData, declared in Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Roboto.<br/>
	/// </remarks>
	public interface IIdentifiedBoolAccessorEntityData :
		IEntityData
	{
		/// <summary>
		/// The type of IdentifiedBoolAccessorEntityData.BoolIdentifier, which differs between games.
		/// </summary>
		/// <remarks>
		/// IIdentifiedBoolAsset?: 'IdentifiedBoolAsset' from Genesis.<br/>
		/// IGameplayTag?: 'GameplayTag' from Roboto.<br/>
		/// </remarks>
		public union BoolIdentifierUnion(IIdentifiedBoolAsset?, IGameplayTag?);

		/// <remarks>
		/// BoolIdentifier: 'IdentifiedBoolAsset' in Genesis, 'GameplayTag' in Roboto.<br/>
		/// Flags: none in Genesis, Roboto.<br/>
		/// </remarks>
		BoolIdentifierUnion BoolIdentifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Value: 'Boolean' in Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: false in Genesis, Roboto.<br/>
		/// </remarks>
		bool Value
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Realm: 'Realm' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: 1 in Roboto.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpdateOutputOnValueChange: 'Boolean' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: false in Roboto.<br/>
		/// </remarks>
		bool UpdateOutputOnValueChange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
