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
	/// FootprintNode, declared in Casablanca, Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Kingston.<br/>
	/// </remarks>
	public interface IFootprintNode :
		IFootprintNodeBase
	{
		/// <summary>
		/// The type of FootprintNode.MaxSpawnCount, which differs between games.
		/// </summary>
		/// <remarks>
		/// ITweakableInt: 'TweakableInt' from Glacier.<br/>
		/// int: 'Int32' from Kingston.<br/>
		/// </remarks>
		public union MaxSpawnCountUnion(ITweakableInt, int);

		/// <remarks>
		/// Prefab: 'PrefabBlueprint' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		IPrefabBlueprint? Prefab
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteriorAllowed: 'Boolean' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// </remarks>
		bool InteriorAllowed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExteriorAllowed: 'Boolean' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// </remarks>
		bool ExteriorAllowed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NeedWall: 'Boolean' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// </remarks>
		bool NeedWall
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PrefabBundleReference: 'BlueprintBundleReference' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IBlueprintBundleReference PrefabBundleReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxSpawnCount: 'TweakableInt' in Glacier, 'Int32' in Kingston.<br/>
		/// Flags: none in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// </remarks>
		MaxSpawnCountUnion MaxSpawnCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Weight: 'TweakableInt' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		ITweakableInt Weight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x8bf16f5c: 'SuppressSpec' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		ISuppressSpec? _field_0x8bf16f5c
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GroupGhosts: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// </remarks>
		bool GroupGhosts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
