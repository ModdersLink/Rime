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
	/// DynamicBlueprintSpawnerData, declared in Madden25, Madden26, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26, Roboto.<br/>
	/// </remarks>
	public interface IDynamicBlueprintSpawnerData :
		IEntityData
	{
		/// <remarks>
		/// InArray: 'DataContainer' in Madden25, Madden26, Roboto.<br/>
		/// Flags: none in Madden25, Madden26, Roboto.<br/>
		/// </remarks>
		IDataContainer? InArray
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Blueprint: 'PrefabBlueprint' in Madden25, Madden26, Roboto.<br/>
		/// Flags: none in Madden25, Madden26, Roboto.<br/>
		/// </remarks>
		IPrefabBlueprint? Blueprint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpawnOnActivate: 'Boolean' in Madden25, Madden26, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Roboto, Blittable in Madden26.<br/>
		/// Default: true in Madden25, Madden26, Roboto.<br/>
		/// </remarks>
		bool SpawnOnActivate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
