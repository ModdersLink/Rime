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
	/// StatsCategoryConsumableData, declared in Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Warsaw.<br/>
	/// </remarks>
	public interface IStatsCategoryConsumableData :
		IStatsCategoryBaseData
	{
		/// <remarks>
		/// UnlockInfos: 'BasicUnlockInfo[]' in Warsaw.<br/>
		/// Flags: none in Warsaw.<br/>
		/// </remarks>
		IList<IBasicUnlockInfo> UnlockInfos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
