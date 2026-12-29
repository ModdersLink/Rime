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
	/// DisableSoldierWeaponsEntityData, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca.<br/>
	/// </remarks>
	public interface IDisableSoldierWeaponsEntityData :
		IEntityData
	{
		/// <remarks>
		/// OnlyForTeam: 'TeamId' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 0 in Casablanca.<br/>
		/// </remarks>
		TeamId OnlyForTeam
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnlockIdentifiers: 'UInt32[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<uint> UnlockIdentifiers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsActive: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: false in Casablanca.<br/>
		/// </remarks>
		bool IsActive
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
