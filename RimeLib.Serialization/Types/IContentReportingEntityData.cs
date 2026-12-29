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
	/// ContentReportingEntityData, declared in Excalibur, Genesis, Jupiter, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Jupiter, Roboto.<br/>
	/// </remarks>
	public interface IContentReportingEntityData :
		IEntityData
	{
		/// <summary>
		/// The type of ContentReportingEntityData.ContentAuthor, which differs between games.
		/// </summary>
		/// <remarks>
		/// long: 'Int64' from Excalibur, Genesis, Roboto.<br/>
		/// string: 'CString' from Jupiter.<br/>
		/// </remarks>
		public union ContentAuthorUnion(long, string);

		/// <summary>
		/// The type of ContentReportingEntityData.ContentType, which differs between games.
		/// </summary>
		/// <remarks>
		/// UGCContentType: 'UGCContentType' from Excalibur, Roboto.<br/>
		/// int: 'Int32' from Genesis, Jupiter.<br/>
		/// </remarks>
		public union ContentTypeUnion(UGCContentType, int);

		/// <summary>
		/// The type of ContentReportingEntityData.CategoryType, which differs between games.
		/// </summary>
		/// <remarks>
		/// UGCCategoryType: 'UGCCategoryType' from Excalibur, Roboto.<br/>
		/// int: 'Int32' from Genesis, Jupiter.<br/>
		/// </remarks>
		public union CategoryTypeUnion(UGCCategoryType, int);

		/// <remarks>
		/// Vehicle: 'ItemWrt' in Excalibur, Roboto.<br/>
		/// Flags: none in Excalibur, Roboto.<br/>
		/// </remarks>
		IItemWrt? Vehicle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ContentAuthor: 'Int64' in Excalibur, Genesis, Roboto, 'CString' in Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Roboto, LayoutImmutable in Jupiter.<br/>
		/// Default: 0 in Excalibur, Genesis, Roboto, "" in Jupiter.<br/>
		/// </remarks>
		ContentAuthorUnion ContentAuthor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RecordName: 'CString' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: LayoutImmutable in Excalibur, Genesis, Roboto.<br/>
		/// Default: "" in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		string RecordName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ContentId: 'UInt64' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Roboto.<br/>
		/// Default: 0 in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		ulong ContentId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WrapSlotItemId: 'UInt64' in Excalibur, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: 0 in Excalibur, Roboto.<br/>
		/// </remarks>
		ulong WrapSlotItemId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ContentType: 'UGCContentType' in Excalibur, Roboto, 'Int32' in Genesis, Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: 0 in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		ContentTypeUnion ContentType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CategoryType: 'UGCCategoryType' in Excalibur, Roboto, 'Int32' in Genesis, Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: 0 in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		CategoryTypeUnion CategoryType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
