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
	/// InteractionFeatureAsset, declared in FC25, FC26, Glacier, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface IInteractionFeatureAsset :
		IAnimatableFeatureAsset
	{
		/// <remarks>
		/// ContextBundles: 'ContextBundleAsset[]' in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IList<IContextBundleAsset?> ContextBundles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// QueryTasks: 'QueryTaskAsset[]' in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IList<IQueryTaskAsset?> QueryTasks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OneShotQueryTasks: 'QueryTaskAsset[]' in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IList<IQueryTaskAsset?> OneShotQueryTasks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Drivers: 'SceneDriverAsset[]' in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IList<ISceneDriverAsset?> Drivers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractionFeaturePtr: 'PointerAsset' in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IPointerAsset? InteractionFeaturePtr
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// QueryGroupAsset: 'QueryGroupAsset' in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IQueryGroupAsset? QueryGroupAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CollisionWorldPtr: 'PointerAsset' in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IPointerAsset? CollisionWorldPtr
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VolumeCullingTable: 'CullingTableAsset' in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		ICullingTableAsset? VolumeCullingTable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RayCullingTable: 'CullingTableAsset' in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		ICullingTableAsset? RayCullingTable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimatableCulling: 'AnimatableCullingSetting' in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Morrison, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0 in FC25, FC26, Glacier, Madden25, Morrison.<br/>
		/// </remarks>
		AnimatableCullingSetting AnimatableCulling
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
