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
	/// PhysicsIKFeatureAsset, declared in FC25, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, Morrison.<br/>
	/// </remarks>
	public interface IPhysicsIKFeatureAsset :
		IRigFeatureAsset
	{
		/// <remarks>
		/// PhysicsAssembly: 'PhysicsAssemblyAsset' in FC25, Morrison.<br/>
		/// Flags: none in FC25, Morrison.<br/>
		/// </remarks>
		IPhysicsAssemblyAsset? PhysicsAssembly
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChainList: 'PhysicsIKChainListAsset' in FC25, Morrison.<br/>
		/// Flags: none in FC25, Morrison.<br/>
		/// </remarks>
		IPhysicsIKChainListAsset? ChainList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// JointToPartMap: 'Int32[]' in FC25, Morrison.<br/>
		/// Flags: none in FC25, Morrison.<br/>
		/// </remarks>
		IList<int> JointToPartMap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PartToJointMap: 'Int32[]' in FC25, Morrison.<br/>
		/// Flags: none in FC25, Morrison.<br/>
		/// </remarks>
		IList<int> PartToJointMap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
