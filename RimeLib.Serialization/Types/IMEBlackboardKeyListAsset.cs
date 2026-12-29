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
	/// MEBlackboardKeyListAsset, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IMEBlackboardKeyListAsset :
		IBlackboardKeyListAsset
	{
		/// <remarks>
		/// SelfBlackboard: 'BlackboardData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { Key: 0, Unique: false, Serialize: false } in Contact.<br/>
		/// </remarks>
		IBlackboardData SelfBlackboard
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AIBlackboard: 'BlackboardData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { Key: 0, Unique: false, Serialize: false } in Contact.<br/>
		/// </remarks>
		IBlackboardData AIBlackboard
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CameraBlackboard: 'BlackboardData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { Key: 0, Unique: false, Serialize: false } in Contact.<br/>
		/// </remarks>
		IBlackboardData CameraBlackboard
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
