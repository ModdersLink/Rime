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
	/// CopyGameStateValueDriverAsset, declared in FC25, FC26, Glacier, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface ICopyGameStateValueDriverAsset :
		IDriverAsset
	{
		/// <remarks>
		/// IntegerElementKeys: 'Int32[]' in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IList<int> IntegerElementKeys
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GSIntegerAssets: 'AntAsset[]' in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IList<IAntAsset?> GSIntegerAssets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FloatElementKeys: 'Int32[]' in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IList<int> FloatElementKeys
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GSFloatAssets: 'AntAsset[]' in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IList<IAntAsset?> GSFloatAssets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BooleanElementKeys: 'Int32[]' in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IList<int> BooleanElementKeys
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GSBooleanAssets: 'AntAsset[]' in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IList<IAntAsset?> GSBooleanAssets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IntegerGroupId: 'GroupId' in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Morrison, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: -1 in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		GroupId IntegerGroupId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FloatGroupId: 'GroupId' in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Morrison, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: -1 in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		GroupId FloatGroupId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BooleanGroupId: 'GroupId' in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Morrison, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: -1 in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		GroupId BooleanGroupId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
