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
	/// NFSControllableEntityData, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// </remarks>
	public interface INFSControllableEntityData :
		IControllableEntityData
	{
		/// <remarks>
		/// ItemTagsGameStates: 'AntRef[]' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IList<IAntRef> ItemTagsGameStates
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ResetExpressionRigOpState: 'AntRef' in Excalibur.<br/>
		/// Flags: Blittable in Excalibur.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Excalibur.<br/>
		/// </remarks>
		IAntRef ResetExpressionRigOpState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
