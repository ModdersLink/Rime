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
	/// SquadDeployQuickmatchData, declared in Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Warsaw.<br/>
	/// </remarks>
	public interface ISquadDeployQuickmatchData :
		ICustomOptionData
	{
		/// <remarks>
		/// MapPacks: 'SquadDeployMapPackData[]' in Warsaw.<br/>
		/// Flags: none in Warsaw.<br/>
		/// </remarks>
		IList<ISquadDeployMapPackData> MapPacks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
