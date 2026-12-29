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
	/// TargetedRollItemTypeInfoEntityData, declared in Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Roboto.<br/>
	/// </remarks>
	public interface ITargetedRollItemTypeInfoEntityData :
		IEntityData
	{
		/// <remarks>
		/// Categories: 'PartType[]' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IList<IPartType> Categories
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ItemToReward: 'ItemWrt' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IItemWrt? ItemToReward
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
