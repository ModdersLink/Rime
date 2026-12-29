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
	/// FootballMatchConditionsDataSourceData, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IFootballMatchConditionsDataSourceData :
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
	}
}
