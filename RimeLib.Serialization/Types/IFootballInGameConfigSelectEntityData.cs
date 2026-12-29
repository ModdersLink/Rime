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
	/// FootballInGameConfigSelectEntityData, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IFootballInGameConfigSelectEntityData :
		IEntityData
	{
		/// <remarks>
		/// DataSpecs: 'FootballInGameConfigDataSpec[]' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IList<IFootballInGameConfigDataSpec> DataSpecs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InitUpdate: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: true in Madden25, Madden26.<br/>
		/// </remarks>
		bool InitUpdate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
