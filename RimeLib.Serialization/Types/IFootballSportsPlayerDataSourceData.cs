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
	/// FootballSportsPlayerDataSourceData, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IFootballSportsPlayerDataSourceData :
		IEntityData
	{
		/// <remarks>
		/// InterfaceFactory: 'FootballInterfaceFactoryHandle' in Madden25, Madden26.<br/>
		/// Flags: Blittable in Madden25, Madden26.<br/>
		/// Default: { Handle: 0 } in Madden25, Madden26.<br/>
		/// </remarks>
		IFootballInterfaceFactoryHandle InterfaceFactory
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SportsPlayerId: 'Int32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0 in Madden25, Madden26.<br/>
		/// </remarks>
		int SportsPlayerId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
