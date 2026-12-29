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
	/// OutputData, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IOutputData :
		IAsset
	{
		/// <remarks>
		/// RimeUIAptTextureMsgData: 'RimeUIAptTextureMsgData' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// Default: { RimeUIBlueprintName: "", TextureId: "", Height: 0.0, Width: 0.0 } in Madden25.<br/>
		/// </remarks>
		IRimeUIAptTextureMsgData RimeUIAptTextureMsgData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerCardUIData: 'PlayerCardUIData' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// Default: { BlazeIdsSmall: null, BlazeIds: null, Index: 0, IsSmall: false } in Madden25.<br/>
		/// </remarks>
		IPlayerCardUIData PlayerCardUIData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BackgroundImage: 'CString' in Madden25, Madden26.<br/>
		/// Flags: LayoutImmutable in Madden25, none in Madden26.<br/>
		/// Default: "" in Madden25.<br/>
		/// </remarks>
		string BackgroundImage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BackgroundMovie: 'CString' in Madden25, Madden26.<br/>
		/// Flags: LayoutImmutable in Madden25, none in Madden26.<br/>
		/// Default: "" in Madden25.<br/>
		/// </remarks>
		string BackgroundMovie
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LoadingAnimationData: 'LoadingAnimationData' in Madden25, Madden26.<br/>
		/// Flags: Blittable in Madden25, Madden26.<br/>
		/// Default: { Position: { x: 0.0, y: 0.0 }, Size: { x: 0.0, y: 0.0 } } in Madden25.<br/>
		/// </remarks>
		ILoadingAnimationData LoadingAnimationData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FullScreenColor: 'Int32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0 in Madden25.<br/>
		/// </remarks>
		int FullScreenColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PrimaryColor: 'Int32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0 in Madden25.<br/>
		/// </remarks>
		int PrimaryColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AuxImage: 'Int32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: -1 in Madden25.<br/>
		/// </remarks>
		int AuxImage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SecondaryColor: 'Int32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0 in Madden25.<br/>
		/// </remarks>
		int SecondaryColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NewsUrl: 'CString' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		string NewsUrl
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BackgroundUrl: 'CString' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		string BackgroundUrl
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseRenderSideTiming: 'Boolean' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// </remarks>
		bool UseRenderSideTiming
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
