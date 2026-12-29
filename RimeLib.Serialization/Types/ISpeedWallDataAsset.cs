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
	/// SpeedWallDataAsset, declared in Excalibur, Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Roboto.<br/>
	/// </remarks>
	public interface ISpeedWallDataAsset :
		IDataContainerPolicyAsset
	{
		/// <summary>
		/// The type of SpeedWallDataAsset.GameModeIds, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;uint&gt;: 'UInt32[]' from Excalibur.<br/>
		/// IList&lt;IGameModeId?&gt;: 'GameModeId[]' from Genesis, Roboto.<br/>
		/// </remarks>
		public union GameModeIdsUnion(IList<uint>, IList<IGameModeId?>);

		/// <remarks>
		/// GameModeIds: 'UInt32[]' in Excalibur, 'GameModeId[]' in Genesis, Roboto.<br/>
		/// Flags: none in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		GameModeIdsUnion GameModeIds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CategoryName: 'CString' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: LayoutImmutable in Excalibur, Genesis, Roboto.<br/>
		/// Default: "" in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		string CategoryName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Stats: 'SpeedWallDataProperty[]' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: none in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		IList<ISpeedWallDataProperty> Stats
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
