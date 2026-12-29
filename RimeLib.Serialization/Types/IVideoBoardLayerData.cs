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
	/// VideoBoardLayerData, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IVideoBoardLayerData
	{
		/// <remarks>
		/// ImageLayer: 'VideoBoardImageData' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// Default: { Image: "", Position: { x: 0.0, y: 0.0 }, Size: { x: 0.0, y: 0.0 }, FillVideoBoard: true } in Madden25, Madden26.<br/>
		/// </remarks>
		IVideoBoardImageData ImageLayer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MovieLayer: 'VideoBoardMovieData' in Madden25, Madden26.<br/>
		/// Flags: Blittable in Madden25, Madden26.<br/>
		/// Default: { Size: { x: 0.0, y: 0.0 }, Position: { x: 0.0, y: 0.0 }, Movie: 0, FillVideoBoard: true, ShouldLoop: false } in Madden25, Madden26.<br/>
		/// </remarks>
		IVideoBoardMovieData MovieLayer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsLeftVideoBoard: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: false in Madden25, Madden26.<br/>
		/// </remarks>
		bool IsLeftVideoBoard
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
