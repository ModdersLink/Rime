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
	/// ClientAntControllerEntityData, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// </remarks>
	public interface IClientAntControllerEntityData :
		IGameEntityData
	{
		/// <remarks>
		/// ControllerAsset: 'AntRef' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { AssetId: -1 } in NFS12.<br/>
		/// </remarks>
		IAntRef ControllerAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EndBehavior: 'EndBehavior' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: 0 in NFS12.<br/>
		/// </remarks>
		EndBehavior EndBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameSateValues: 'GameStateData[]' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IList<IGameStateData?> GameSateValues
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
