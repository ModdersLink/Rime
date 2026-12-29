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
	/// PhysicsBalanceRigOpAsset, declared in FC25, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, Morrison.<br/>
	/// </remarks>
	public interface IPhysicsBalanceRigOpAsset :
		IRigOpAsset
	{
		/// <remarks>
		/// HumanoidTemplate: 'BaseJointMapTemplateAsset' in FC25, Morrison.<br/>
		/// Flags: none in FC25, Morrison.<br/>
		/// </remarks>
		IBaseJointMapTemplateAsset? HumanoidTemplate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FootHeightThreshold: 'Float32' in FC25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Morrison.<br/>
		/// Default: 0.1 in FC25, Morrison.<br/>
		/// </remarks>
		float FootHeightThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
