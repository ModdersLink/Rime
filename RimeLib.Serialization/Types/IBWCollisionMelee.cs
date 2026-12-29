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
	/// BWCollisionMelee, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IBWCollisionMelee :
		IBWCollision
	{
		/// <remarks>
		/// Impact: 'DA3ImpactDescriptor' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IDA3ImpactDescriptor? Impact
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CollisionId: 'CString' in DAI.<br/>
		/// Flags: LayoutImmutable in DAI.<br/>
		/// Default: "" in DAI.<br/>
		/// </remarks>
		string CollisionId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BakedTransforms: 'BakedCollisionKeyframe[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<IBakedCollisionKeyframe> BakedTransforms
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
