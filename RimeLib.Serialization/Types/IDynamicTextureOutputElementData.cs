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
	/// DynamicTextureOutputElementData, declared in Incom, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IDynamicTextureOutputElementData :
		IWSUIElementEntityData,
		IWSUISoloBatchableElementData
	{
		/// <remarks>
		/// RenderingAlgorithm: 'DynamicTextureRenderingAlgorithm' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: none in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		IDynamicTextureRenderingAlgorithm? RenderingAlgorithm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShiftTowardsCameraDistance: 'Float32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 0.0 in Incom, Walrus.<br/>
		/// </remarks>
		float ShiftTowardsCameraDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseElementColor: 'Boolean' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: true in Incom, Walrus.<br/>
		/// </remarks>
		bool UseElementColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DepthTestingEnabled: 'Boolean' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: true in Incom, Walrus.<br/>
		/// </remarks>
		bool DepthTestingEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlendMode: 'UIBlendMode' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: 1 in Whiteshark.<br/>
		/// </remarks>
		new UIBlendMode BlendMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
