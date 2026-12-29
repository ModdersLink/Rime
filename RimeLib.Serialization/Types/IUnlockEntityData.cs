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
	/// UnlockEntityData, declared in Casablanca, Excalibur, Glacier, Havana, Kingston, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Excalibur, Glacier, Havana, Kingston, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface IUnlockEntityData :
		IEntityData
	{
		/// <remarks>
		/// Realm: 'Realm' in Casablanca, Excalibur, Glacier, Havana, Kingston, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Excalibur, Havana, Kingston, Tunguska, Warsaw, Blittable in Glacier.<br/>
		/// Default: 1 in Casablanca, Glacier, Havana, Kingston, Tunguska, Warsaw, 0 in Excalibur.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnlockGuids: 'Guid[]' in Casablanca, Glacier, Havana, Kingston, Tunguska, Warsaw.<br/>
		/// Flags: none in Casablanca, Glacier, Havana, Kingston, Tunguska, Warsaw.<br/>
		/// </remarks>
		IList<Guid> UnlockGuids
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Logic: 'UnlockEntityLogic' in Casablanca, Glacier, Havana, Kingston, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, Tunguska, Warsaw, Blittable in Glacier.<br/>
		/// Default: 0 in Casablanca, Glacier, Havana, Kingston, Tunguska, Warsaw.<br/>
		/// </remarks>
		UnlockEntityLogic Logic
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ContextPlayerQueryType: 'UnlockEntityPlayerQueryType' in Casablanca, Glacier, Havana, Kingston, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, Tunguska, Warsaw, Blittable in Glacier.<br/>
		/// Default: 0 in Casablanca, Glacier, Havana, Kingston, Tunguska, Warsaw.<br/>
		/// </remarks>
		UnlockEntityPlayerQueryType ContextPlayerQueryType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ServerUsePrevIfNoCurrChar: 'Boolean' in Casablanca, Kingston, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Warsaw.<br/>
		/// Default: false in Casablanca, Kingston, Tunguska, Warsaw.<br/>
		/// </remarks>
		bool ServerUsePrevIfNoCurrChar
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InvertTest: 'Boolean' in Casablanca, Glacier, Havana, Kingston, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, Tunguska, Warsaw, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Glacier, Havana, Kingston, Tunguska, Warsaw.<br/>
		/// </remarks>
		bool InvertTest
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ContextPlayer: 'Boolean' in Casablanca, Glacier, Havana, Kingston, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, Tunguska, Warsaw, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Glacier, Havana, Kingston, Tunguska, Warsaw.<br/>
		/// </remarks>
		bool ContextPlayer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnlockAsset: 'UnlockAssetBase' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IUnlockAssetBase? UnlockAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Unlock: 'UnlockAssetBase' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IUnlockAssetBase? Unlock
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SingleUnlockIndex: 'Int32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Glacier, Kingston.<br/>
		/// </remarks>
		int SingleUnlockIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ContextPlayerUnlockSlot: 'WeaponSlot' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 11 in Havana.<br/>
		/// </remarks>
		WeaponSlot ContextPlayerUnlockSlot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
