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
	/// GrabbingSceneOpAsset, declared in FC25, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface IGrabbingSceneOpAsset :
		ISceneOpAsset
	{
		/// <remarks>
		/// PipelineConfiguration: 'PhysicsPipelineDataAsset' in FC25, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in FC25, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IPhysicsPipelineDataAsset? PipelineConfiguration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
