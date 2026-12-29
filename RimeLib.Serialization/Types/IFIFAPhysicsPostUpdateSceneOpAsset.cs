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
	/// FIFAPhysicsPostUpdateSceneOpAsset, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// Default of PhysicsPostUpdateSceneOpAsset.UsePerAnimatableScheduler: true in FC26.<br/>
	/// </remarks>
	public interface IFIFAPhysicsPostUpdateSceneOpAsset :
		IPhysicsPostUpdateSceneOpAsset
	{
		/// <remarks>
		/// CallbacksAsset: 'FIFAPhysicsCallbacksAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IFIFAPhysicsCallbacksAsset? CallbacksAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
