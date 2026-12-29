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
	/// GameProjectileTransformProviderMoverData, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IGameProjectileTransformProviderMoverData :
		IGameProjectileMoverData
	{
		/// <remarks>
		/// AttachmentPoint: 'TransformProvider' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		ITransformProvider? AttachmentPoint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ModifierData: 'GameProjectileLocalSpaceMoverModifierData[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<IGameProjectileLocalSpaceMoverModifierData?> ModifierData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
