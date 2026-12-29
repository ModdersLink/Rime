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
	/// GameplayInputAbstractionEntityData, declared in Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden26.<br/>
	/// </remarks>
	public interface IGameplayInputAbstractionEntityData :
		IEntityData
	{
		/// <remarks>
		/// InputAbstractionConfigList: 'GameplayInputAbstractionConfig[]' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IList<IGameplayInputAbstractionConfig> InputAbstractionConfigList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ImageLibraryIndex: 'Int32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 0 in Madden26.<br/>
		/// </remarks>
		int ImageLibraryIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
