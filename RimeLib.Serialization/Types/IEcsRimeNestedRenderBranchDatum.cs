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
	/// EcsRimeNestedRenderBranchDatum, declared in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
	/// </remarks>
	public interface IEcsRimeNestedRenderBranchDatum
	{
		/// <summary>
		/// The type of EcsRimeNestedRenderBranchDatum.RenderBranchHandle, which differs between games.
		/// </summary>
		/// <remarks>
		/// IEcsRimeScreenHandle: 'EcsRimeScreenHandle' from Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// IEcsRimeDisplayHandle: 'EcsRimeDisplayHandle' from FC25, Madden25.<br/>
		/// </remarks>
		public union RenderBranchHandleUnion(IEcsRimeScreenHandle, IEcsRimeDisplayHandle);

		/// <remarks>
		/// RenderOrderIndex: 'UInt32' in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 4294967295 in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		uint RenderOrderIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderBranchHandle: 'EcsRimeScreenHandle' in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, 'EcsRimeDisplayHandle' in FC25, Madden25.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		RenderBranchHandleUnion RenderBranchHandle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HierarchyIndex: 'UInt32' in FC25, Madden25.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: 4294967295 in FC25, Madden25.<br/>
		/// </remarks>
		uint HierarchyIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
