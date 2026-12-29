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
	/// FIFAPhysicsUpdateSceneOpAsset, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface IFIFAPhysicsUpdateSceneOpAsset :
		IPhysicsUpdateSceneOpAsset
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

		/// <remarks>
		/// FIFASimWorldPointer: 'PointerAsset' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IPointerAsset? FIFASimWorldPointer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
