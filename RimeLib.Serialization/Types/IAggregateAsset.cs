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
	/// AggregateAsset, declared in FC25, FC26, Glacier, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface IAggregateAsset :
		ICollisionVolumeAsset
	{
		/// <summary>
		/// The type of AggregateAsset.Child, which differs between games.
		/// </summary>
		/// <remarks>
		/// Void: 'Void' from FC25.<br/>
		/// IList&lt;ICollisionVolumeAsset?&gt;: 'CollisionVolumeAsset[]' from FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		public union ChildUnion(Void, IList<ICollisionVolumeAsset?>);

		/// <remarks>
		/// Child: 'Void' in FC25, 'CollisionVolumeAsset[]' in FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		ChildUnion Child
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
