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
	/// ClientEventIfGameStateSwitchEntityData, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// </remarks>
	public interface IClientEventIfGameStateSwitchEntityData :
		IGameEntityData
	{
		/// <remarks>
		/// BoolGameStateAsset: 'AntRef' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { AssetId: -1 } in NFS12.<br/>
		/// </remarks>
		IAntRef BoolGameStateAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SetGameStateFalseAtEnd: 'Boolean' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: true in NFS12.<br/>
		/// </remarks>
		bool SetGameStateFalseAtEnd
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
